namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo289 =
    | Foo of Foo288
    | Bar

[<RequireQualifiedAccess>]
module Foo289 =
    let foo: Foo289 = Foo289.Foo Foo288.foo

    let tryGetFoo (foo: Foo289) : Foo288 option =
        match foo with
        | Foo289.Foo foo -> Some foo
        | Foo289.Bar -> None
