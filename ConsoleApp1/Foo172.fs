namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo172 =
    | Foo of Foo171
    | Bar

[<RequireQualifiedAccess>]
module Foo172 =
    let foo: Foo172 = Foo172.Foo Foo171.foo

    let tryGetFoo (foo: Foo172) : Foo171 option =
        match foo with
        | Foo172.Foo foo -> Some foo
        | Foo172.Bar -> None
