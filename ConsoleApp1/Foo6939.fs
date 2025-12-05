namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6939 =
    | Foo of Foo6938
    | Bar

[<RequireQualifiedAccess>]
module Foo6939 =
    let foo: Foo6939 = Foo6939.Foo Foo6938.foo

    let tryGetFoo (foo: Foo6939) : Foo6938 option =
        match foo with
        | Foo6939.Foo foo -> Some foo
        | Foo6939.Bar -> None
