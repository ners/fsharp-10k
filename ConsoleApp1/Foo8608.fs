namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8608 =
    | Foo of Foo8607
    | Bar

[<RequireQualifiedAccess>]
module Foo8608 =
    let foo: Foo8608 = Foo8608.Foo Foo8607.foo

    let tryGetFoo (foo: Foo8608) : Foo8607 option =
        match foo with
        | Foo8608.Foo foo -> Some foo
        | Foo8608.Bar -> None
