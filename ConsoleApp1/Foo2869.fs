namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2869 =
    | Foo of Foo2868
    | Bar

[<RequireQualifiedAccess>]
module Foo2869 =
    let foo: Foo2869 = Foo2869.Foo Foo2868.foo

    let tryGetFoo (foo: Foo2869) : Foo2868 option =
        match foo with
        | Foo2869.Foo foo -> Some foo
        | Foo2869.Bar -> None
