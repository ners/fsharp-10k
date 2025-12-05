namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo200 =
    | Foo of Foo199
    | Bar

[<RequireQualifiedAccess>]
module Foo200 =
    let foo: Foo200 = Foo200.Foo Foo199.foo

    let tryGetFoo (foo: Foo200) : Foo199 option =
        match foo with
        | Foo200.Foo foo -> Some foo
        | Foo200.Bar -> None
