namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2250 =
    | Foo of Foo2249
    | Bar

[<RequireQualifiedAccess>]
module Foo2250 =
    let foo: Foo2250 = Foo2250.Foo Foo2249.foo

    let tryGetFoo (foo: Foo2250) : Foo2249 option =
        match foo with
        | Foo2250.Foo foo -> Some foo
        | Foo2250.Bar -> None
