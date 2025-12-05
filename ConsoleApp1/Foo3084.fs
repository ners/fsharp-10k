namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3084 =
    | Foo of Foo3083
    | Bar

[<RequireQualifiedAccess>]
module Foo3084 =
    let foo: Foo3084 = Foo3084.Foo Foo3083.foo

    let tryGetFoo (foo: Foo3084) : Foo3083 option =
        match foo with
        | Foo3084.Foo foo -> Some foo
        | Foo3084.Bar -> None
