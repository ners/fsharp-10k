namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo105 =
    | Foo of Foo104
    | Bar

[<RequireQualifiedAccess>]
module Foo105 =
    let foo: Foo105 = Foo105.Foo Foo104.foo

    let tryGetFoo (foo: Foo105) : Foo104 option =
        match foo with
        | Foo105.Foo foo -> Some foo
        | Foo105.Bar -> None
