namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5912 =
    | Foo of Foo5911
    | Bar

[<RequireQualifiedAccess>]
module Foo5912 =
    let foo: Foo5912 = Foo5912.Foo Foo5911.foo

    let tryGetFoo (foo: Foo5912) : Foo5911 option =
        match foo with
        | Foo5912.Foo foo -> Some foo
        | Foo5912.Bar -> None
