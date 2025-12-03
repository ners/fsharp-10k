namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8729 = Foo of Foo8728 | Bar

[<RequireQualifiedAccess>]
module Foo8729 =
    let foo: Foo8729 = Foo8729.Foo Foo8728.foo
