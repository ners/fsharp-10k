namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1306 =
    | Foo of Foo1305
    | Bar

[<RequireQualifiedAccess>]
module Foo1306 =
    let foo: Foo1306 = Foo1306.Foo Foo1305.foo

    let tryGetFoo (foo: Foo1306) : Foo1305 option =
        match foo with
        | Foo1306.Foo foo -> Some foo
        | Foo1306.Bar -> None
