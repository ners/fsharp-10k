namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo36 =
    | Foo of Foo35
    | Bar

[<RequireQualifiedAccess>]
module Foo36 =
    let foo: Foo36 = Foo36.Foo Foo35.foo

    let tryGetFoo (foo: Foo36) : Foo35 option =
        match foo with
        | Foo36.Foo foo -> Some foo
        | Foo36.Bar -> None
