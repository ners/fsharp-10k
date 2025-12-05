namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6938 =
    | Foo of Foo6937
    | Bar

[<RequireQualifiedAccess>]
module Foo6938 =
    let foo: Foo6938 = Foo6938.Foo Foo6937.foo

    let tryGetFoo (foo: Foo6938) : Foo6937 option =
        match foo with
        | Foo6938.Foo foo -> Some foo
        | Foo6938.Bar -> None
