namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8355 =
    | Foo of Foo8354
    | Bar

[<RequireQualifiedAccess>]
module Foo8355 =
    let foo: Foo8355 = Foo8355.Foo Foo8354.foo

    let tryGetFoo (foo: Foo8355) : Foo8354 option =
        match foo with
        | Foo8355.Foo foo -> Some foo
        | Foo8355.Bar -> None
