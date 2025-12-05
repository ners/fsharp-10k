namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo254 =
    | Foo of Foo253
    | Bar

[<RequireQualifiedAccess>]
module Foo254 =
    let foo: Foo254 = Foo254.Foo Foo253.foo

    let tryGetFoo (foo: Foo254) : Foo253 option =
        match foo with
        | Foo254.Foo foo -> Some foo
        | Foo254.Bar -> None
