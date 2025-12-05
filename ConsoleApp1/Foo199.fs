namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo199 =
    | Foo of Foo198
    | Bar

[<RequireQualifiedAccess>]
module Foo199 =
    let foo: Foo199 = Foo199.Foo Foo198.foo

    let tryGetFoo (foo: Foo199) : Foo198 option =
        match foo with
        | Foo199.Foo foo -> Some foo
        | Foo199.Bar -> None
