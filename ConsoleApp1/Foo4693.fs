namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4693 = Foo of Foo4692 | Bar

[<RequireQualifiedAccess>]
module Foo4693 =
    let foo: Foo4693 = Foo4693.Foo Foo4692.foo
