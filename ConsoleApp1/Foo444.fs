namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo444 =
    | Foo of Foo443
    | Bar

[<RequireQualifiedAccess>]
module Foo444 =
    let foo: Foo444 = Foo444.Foo Foo443.foo

    let tryGetFoo (foo: Foo444) : Foo443 option =
        match foo with
        | Foo444.Foo foo -> Some foo
        | Foo444.Bar -> None
