namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8262 =
    | Foo of Foo8261
    | Bar

[<RequireQualifiedAccess>]
module Foo8262 =
    let foo: Foo8262 = Foo8262.Foo Foo8261.foo

    let tryGetFoo (foo: Foo8262) : Foo8261 option =
        match foo with
        | Foo8262.Foo foo -> Some foo
        | Foo8262.Bar -> None
