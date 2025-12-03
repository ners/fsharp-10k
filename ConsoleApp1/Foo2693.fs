namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2693 = Foo of Foo2692 | Bar

[<RequireQualifiedAccess>]
module Foo2693 =
    let foo: Foo2693 = Foo2693.Foo Foo2692.foo
