namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2888 =
    | Foo of Foo2887
    | Bar

[<RequireQualifiedAccess>]
module Foo2888 =
    let foo: Foo2888 = Foo2888.Foo Foo2887.foo

    let tryGetFoo (foo: Foo2888) : Foo2887 option =
        match foo with
        | Foo2888.Foo foo -> Some foo
        | Foo2888.Bar -> None
