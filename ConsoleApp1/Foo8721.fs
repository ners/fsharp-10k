namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8721 =
    | Foo of Foo8720
    | Bar

[<RequireQualifiedAccess>]
module Foo8721 =
    let foo: Foo8721 = Foo8721.Foo Foo8720.foo

    let tryGetFoo (foo: Foo8721) : Foo8720 option =
        match foo with
        | Foo8721.Foo foo -> Some foo
        | Foo8721.Bar -> None
