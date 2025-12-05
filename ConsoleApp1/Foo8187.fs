namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8187 =
    | Foo of Foo8186
    | Bar

[<RequireQualifiedAccess>]
module Foo8187 =
    let foo: Foo8187 = Foo8187.Foo Foo8186.foo

    let tryGetFoo (foo: Foo8187) : Foo8186 option =
        match foo with
        | Foo8187.Foo foo -> Some foo
        | Foo8187.Bar -> None
