namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2906 =
    | Foo of Foo2905
    | Bar

[<RequireQualifiedAccess>]
module Foo2906 =
    let foo: Foo2906 = Foo2906.Foo Foo2905.foo

    let tryGetFoo (foo: Foo2906) : Foo2905 option =
        match foo with
        | Foo2906.Foo foo -> Some foo
        | Foo2906.Bar -> None
