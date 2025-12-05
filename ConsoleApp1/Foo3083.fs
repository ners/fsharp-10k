namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3083 =
    | Foo of Foo3082
    | Bar

[<RequireQualifiedAccess>]
module Foo3083 =
    let foo: Foo3083 = Foo3083.Foo Foo3082.foo

    let tryGetFoo (foo: Foo3083) : Foo3082 option =
        match foo with
        | Foo3083.Foo foo -> Some foo
        | Foo3083.Bar -> None
