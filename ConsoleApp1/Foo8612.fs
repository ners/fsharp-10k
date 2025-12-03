namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8612 = Foo of Foo8611 | Bar

[<RequireQualifiedAccess>]
module Foo8612 =
    let foo: Foo8612 = Foo8612.Foo Foo8611.foo
