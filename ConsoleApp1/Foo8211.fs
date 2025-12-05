namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8211 =
    | Foo of Foo8210
    | Bar

[<RequireQualifiedAccess>]
module Foo8211 =
    let foo: Foo8211 = Foo8211.Foo Foo8210.foo

    let tryGetFoo (foo: Foo8211) : Foo8210 option =
        match foo with
        | Foo8211.Foo foo -> Some foo
        | Foo8211.Bar -> None
