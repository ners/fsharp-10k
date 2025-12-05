namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1307 =
    | Foo of Foo1306
    | Bar

[<RequireQualifiedAccess>]
module Foo1307 =
    let foo: Foo1307 = Foo1307.Foo Foo1306.foo

    let tryGetFoo (foo: Foo1307) : Foo1306 option =
        match foo with
        | Foo1307.Foo foo -> Some foo
        | Foo1307.Bar -> None
