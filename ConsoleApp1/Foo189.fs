namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo189 =
    | Foo of Foo188
    | Bar

[<RequireQualifiedAccess>]
module Foo189 =
    let foo: Foo189 = Foo189.Foo Foo188.foo

    let tryGetFoo (foo: Foo189) : Foo188 option =
        match foo with
        | Foo189.Foo foo -> Some foo
        | Foo189.Bar -> None
