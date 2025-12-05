namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo790 =
    | Foo of Foo789
    | Bar

[<RequireQualifiedAccess>]
module Foo790 =
    let foo: Foo790 = Foo790.Foo Foo789.foo

    let tryGetFoo (foo: Foo790) : Foo789 option =
        match foo with
        | Foo790.Foo foo -> Some foo
        | Foo790.Bar -> None
