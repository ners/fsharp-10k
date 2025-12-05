namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8282 =
    | Foo of Foo8281
    | Bar

[<RequireQualifiedAccess>]
module Foo8282 =
    let foo: Foo8282 = Foo8282.Foo Foo8281.foo

    let tryGetFoo (foo: Foo8282) : Foo8281 option =
        match foo with
        | Foo8282.Foo foo -> Some foo
        | Foo8282.Bar -> None
