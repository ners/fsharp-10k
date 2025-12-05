namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6423 =
    | Foo of Foo6422
    | Bar

[<RequireQualifiedAccess>]
module Foo6423 =
    let foo: Foo6423 = Foo6423.Foo Foo6422.foo

    let tryGetFoo (foo: Foo6423) : Foo6422 option =
        match foo with
        | Foo6423.Foo foo -> Some foo
        | Foo6423.Bar -> None
