namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2945 =
    | Foo of Foo2944
    | Bar

[<RequireQualifiedAccess>]
module Foo2945 =
    let foo: Foo2945 = Foo2945.Foo Foo2944.foo

    let tryGetFoo (foo: Foo2945) : Foo2944 option =
        match foo with
        | Foo2945.Foo foo -> Some foo
        | Foo2945.Bar -> None
