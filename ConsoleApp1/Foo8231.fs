namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8231 =
    | Foo of Foo8230
    | Bar

[<RequireQualifiedAccess>]
module Foo8231 =
    let foo: Foo8231 = Foo8231.Foo Foo8230.foo

    let tryGetFoo (foo: Foo8231) : Foo8230 option =
        match foo with
        | Foo8231.Foo foo -> Some foo
        | Foo8231.Bar -> None
