namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo324 =
    | Foo of Foo323
    | Bar

[<RequireQualifiedAccess>]
module Foo324 =
    let foo: Foo324 = Foo324.Foo Foo323.foo

    let tryGetFoo (foo: Foo324) : Foo323 option =
        match foo with
        | Foo324.Foo foo -> Some foo
        | Foo324.Bar -> None
