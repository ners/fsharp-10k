namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2944 =
    | Foo of Foo2943
    | Bar

[<RequireQualifiedAccess>]
module Foo2944 =
    let foo: Foo2944 = Foo2944.Foo Foo2943.foo

    let tryGetFoo (foo: Foo2944) : Foo2943 option =
        match foo with
        | Foo2944.Foo foo -> Some foo
        | Foo2944.Bar -> None
