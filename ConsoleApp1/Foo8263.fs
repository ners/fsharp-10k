namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8263 =
    | Foo of Foo8262
    | Bar

[<RequireQualifiedAccess>]
module Foo8263 =
    let foo: Foo8263 = Foo8263.Foo Foo8262.foo

    let tryGetFoo (foo: Foo8263) : Foo8262 option =
        match foo with
        | Foo8263.Foo foo -> Some foo
        | Foo8263.Bar -> None
