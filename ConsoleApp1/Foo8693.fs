namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8693 = Foo of Foo8692 | Bar

[<RequireQualifiedAccess>]
module Foo8693 =
    let foo: Foo8693 = Foo8693.Foo Foo8692.foo
