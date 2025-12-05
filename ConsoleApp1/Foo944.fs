namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo944 =
    | Foo of Foo943
    | Bar

[<RequireQualifiedAccess>]
module Foo944 =
    let foo: Foo944 = Foo944.Foo Foo943.foo

    let tryGetFoo (foo: Foo944) : Foo943 option =
        match foo with
        | Foo944.Foo foo -> Some foo
        | Foo944.Bar -> None
