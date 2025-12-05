namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5733 =
    | Foo of Foo5732
    | Bar

[<RequireQualifiedAccess>]
module Foo5733 =
    let foo: Foo5733 = Foo5733.Foo Foo5732.foo

    let tryGetFoo (foo: Foo5733) : Foo5732 option =
        match foo with
        | Foo5733.Foo foo -> Some foo
        | Foo5733.Bar -> None
