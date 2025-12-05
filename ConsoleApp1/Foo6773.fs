namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6773 =
    | Foo of Foo6772
    | Bar

[<RequireQualifiedAccess>]
module Foo6773 =
    let foo: Foo6773 = Foo6773.Foo Foo6772.foo

    let tryGetFoo (foo: Foo6773) : Foo6772 option =
        match foo with
        | Foo6773.Foo foo -> Some foo
        | Foo6773.Bar -> None
