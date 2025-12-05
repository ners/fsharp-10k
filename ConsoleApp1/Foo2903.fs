namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2903 =
    | Foo of Foo2902
    | Bar

[<RequireQualifiedAccess>]
module Foo2903 =
    let foo: Foo2903 = Foo2903.Foo Foo2902.foo

    let tryGetFoo (foo: Foo2903) : Foo2902 option =
        match foo with
        | Foo2903.Foo foo -> Some foo
        | Foo2903.Bar -> None
