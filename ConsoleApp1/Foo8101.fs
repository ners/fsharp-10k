namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8101 =
    | Foo of Foo8100
    | Bar

[<RequireQualifiedAccess>]
module Foo8101 =
    let foo: Foo8101 = Foo8101.Foo Foo8100.foo

    let tryGetFoo (foo: Foo8101) : Foo8100 option =
        match foo with
        | Foo8101.Foo foo -> Some foo
        | Foo8101.Bar -> None
