namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4072 =
    | Foo of Foo4071
    | Bar

[<RequireQualifiedAccess>]
module Foo4072 =
    let foo: Foo4072 = Foo4072.Foo Foo4071.foo

    let tryGetFoo (foo: Foo4072) : Foo4071 option =
        match foo with
        | Foo4072.Foo foo -> Some foo
        | Foo4072.Bar -> None
