namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4109 =
    | Foo of Foo4108
    | Bar

[<RequireQualifiedAccess>]
module Foo4109 =
    let foo: Foo4109 = Foo4109.Foo Foo4108.foo

    let tryGetFoo (foo: Foo4109) : Foo4108 option =
        match foo with
        | Foo4109.Foo foo -> Some foo
        | Foo4109.Bar -> None
