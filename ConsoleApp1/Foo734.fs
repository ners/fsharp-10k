namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo734 =
    | Foo of Foo733
    | Bar

[<RequireQualifiedAccess>]
module Foo734 =
    let foo: Foo734 = Foo734.Foo Foo733.foo

    let tryGetFoo (foo: Foo734) : Foo733 option =
        match foo with
        | Foo734.Foo foo -> Some foo
        | Foo734.Bar -> None
