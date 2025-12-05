namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6173 =
    | Foo of Foo6172
    | Bar

[<RequireQualifiedAccess>]
module Foo6173 =
    let foo: Foo6173 = Foo6173.Foo Foo6172.foo

    let tryGetFoo (foo: Foo6173) : Foo6172 option =
        match foo with
        | Foo6173.Foo foo -> Some foo
        | Foo6173.Bar -> None
