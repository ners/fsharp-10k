namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo702 = Foo of Foo701 | Bar

[<RequireQualifiedAccess>]
module Foo702 =
    let foo: Foo702 = Foo702.Foo Foo701.foo
