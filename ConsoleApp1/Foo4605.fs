namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4605 =
    | Foo of Foo4604
    | Bar

[<RequireQualifiedAccess>]
module Foo4605 =
    let foo: Foo4605 = Foo4605.Foo Foo4604.foo

    let tryGetFoo (foo: Foo4605) : Foo4604 option =
        match foo with
        | Foo4605.Foo foo -> Some foo
        | Foo4605.Bar -> None
