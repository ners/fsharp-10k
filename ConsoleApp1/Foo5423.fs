namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5423 =
    | Foo of Foo5422
    | Bar

[<RequireQualifiedAccess>]
module Foo5423 =
    let foo: Foo5423 = Foo5423.Foo Foo5422.foo

    let tryGetFoo (foo: Foo5423) : Foo5422 option =
        match foo with
        | Foo5423.Foo foo -> Some foo
        | Foo5423.Bar -> None
