namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4692 =
    | Foo of Foo4691
    | Bar

[<RequireQualifiedAccess>]
module Foo4692 =
    let foo: Foo4692 = Foo4692.Foo Foo4691.foo

    let tryGetFoo (foo: Foo4692) : Foo4691 option =
        match foo with
        | Foo4692.Foo foo -> Some foo
        | Foo4692.Bar -> None
