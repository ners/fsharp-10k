namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6940 =
    | Foo of Foo6939
    | Bar

[<RequireQualifiedAccess>]
module Foo6940 =
    let foo: Foo6940 = Foo6940.Foo Foo6939.foo

    let tryGetFoo (foo: Foo6940) : Foo6939 option =
        match foo with
        | Foo6940.Foo foo -> Some foo
        | Foo6940.Bar -> None
