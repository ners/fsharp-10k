namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo197 =
    | Foo of Foo196
    | Bar

[<RequireQualifiedAccess>]
module Foo197 =
    let foo: Foo197 = Foo197.Foo Foo196.foo

    let tryGetFoo (foo: Foo197) : Foo196 option =
        match foo with
        | Foo197.Foo foo -> Some foo
        | Foo197.Bar -> None
