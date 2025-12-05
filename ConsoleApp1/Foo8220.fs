namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8220 =
    | Foo of Foo8219
    | Bar

[<RequireQualifiedAccess>]
module Foo8220 =
    let foo: Foo8220 = Foo8220.Foo Foo8219.foo

    let tryGetFoo (foo: Foo8220) : Foo8219 option =
        match foo with
        | Foo8220.Foo foo -> Some foo
        | Foo8220.Bar -> None
