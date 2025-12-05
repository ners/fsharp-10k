namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8921 =
    | Foo of Foo8920
    | Bar

[<RequireQualifiedAccess>]
module Foo8921 =
    let foo: Foo8921 = Foo8921.Foo Foo8920.foo

    let tryGetFoo (foo: Foo8921) : Foo8920 option =
        match foo with
        | Foo8921.Foo foo -> Some foo
        | Foo8921.Bar -> None
