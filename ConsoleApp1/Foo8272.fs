namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8272 =
    | Foo of Foo8271
    | Bar

[<RequireQualifiedAccess>]
module Foo8272 =
    let foo: Foo8272 = Foo8272.Foo Foo8271.foo

    let tryGetFoo (foo: Foo8272) : Foo8271 option =
        match foo with
        | Foo8272.Foo foo -> Some foo
        | Foo8272.Bar -> None
