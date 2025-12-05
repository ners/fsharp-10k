namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4683 =
    | Foo of Foo4682
    | Bar

[<RequireQualifiedAccess>]
module Foo4683 =
    let foo: Foo4683 = Foo4683.Foo Foo4682.foo

    let tryGetFoo (foo: Foo4683) : Foo4682 option =
        match foo with
        | Foo4683.Foo foo -> Some foo
        | Foo4683.Bar -> None
