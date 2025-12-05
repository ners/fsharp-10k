namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo109 =
    | Foo of Foo108
    | Bar

[<RequireQualifiedAccess>]
module Foo109 =
    let foo: Foo109 = Foo109.Foo Foo108.foo

    let tryGetFoo (foo: Foo109) : Foo108 option =
        match foo with
        | Foo109.Foo foo -> Some foo
        | Foo109.Bar -> None
