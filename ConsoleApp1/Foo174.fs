namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo174 =
    | Foo of Foo173
    | Bar

[<RequireQualifiedAccess>]
module Foo174 =
    let foo: Foo174 = Foo174.Foo Foo173.foo

    let tryGetFoo (foo: Foo174) : Foo173 option =
        match foo with
        | Foo174.Foo foo -> Some foo
        | Foo174.Bar -> None
