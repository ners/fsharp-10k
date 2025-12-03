namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo607 = Foo of Foo606 | Bar

[<RequireQualifiedAccess>]
module Foo607 =
    let foo: Foo607 = Foo607.Foo Foo606.foo
