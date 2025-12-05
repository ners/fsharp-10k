namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8591 =
    | Foo of Foo8590
    | Bar

[<RequireQualifiedAccess>]
module Foo8591 =
    let foo: Foo8591 = Foo8591.Foo Foo8590.foo

    let tryGetFoo (foo: Foo8591) : Foo8590 option =
        match foo with
        | Foo8591.Foo foo -> Some foo
        | Foo8591.Bar -> None
