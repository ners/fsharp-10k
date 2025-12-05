namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4166 =
    | Foo of Foo4165
    | Bar

[<RequireQualifiedAccess>]
module Foo4166 =
    let foo: Foo4166 = Foo4166.Foo Foo4165.foo

    let tryGetFoo (foo: Foo4166) : Foo4165 option =
        match foo with
        | Foo4166.Foo foo -> Some foo
        | Foo4166.Bar -> None
